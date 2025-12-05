namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8317 =
    | Foo of Foo8316
    | Bar

[<RequireQualifiedAccess>]
module Foo8317 =
    let foo: Foo8317 = Foo8317.Foo Foo8316.foo

    let tryGetFoo (foo: Foo8317) : Foo8316 option =
        match foo with
        | Foo8317.Foo foo -> Some foo
        | Foo8317.Bar -> None
