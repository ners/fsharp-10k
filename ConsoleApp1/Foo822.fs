namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo822 =
    | Foo of Foo821
    | Bar

[<RequireQualifiedAccess>]
module Foo822 =
    let foo: Foo822 = Foo822.Foo Foo821.foo

    let tryGetFoo (foo: Foo822) : Foo821 option =
        match foo with
        | Foo822.Foo foo -> Some foo
        | Foo822.Bar -> None
