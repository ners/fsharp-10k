namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3059 =
    | Foo of Foo3058
    | Bar

[<RequireQualifiedAccess>]
module Foo3059 =
    let foo: Foo3059 = Foo3059.Foo Foo3058.foo

    let tryGetFoo (foo: Foo3059) : Foo3058 option =
        match foo with
        | Foo3059.Foo foo -> Some foo
        | Foo3059.Bar -> None
