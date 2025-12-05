namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3317 =
    | Foo of Foo3316
    | Bar

[<RequireQualifiedAccess>]
module Foo3317 =
    let foo: Foo3317 = Foo3317.Foo Foo3316.foo

    let tryGetFoo (foo: Foo3317) : Foo3316 option =
        match foo with
        | Foo3317.Foo foo -> Some foo
        | Foo3317.Bar -> None
