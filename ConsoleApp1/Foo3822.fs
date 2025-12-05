namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3822 =
    | Foo of Foo3821
    | Bar

[<RequireQualifiedAccess>]
module Foo3822 =
    let foo: Foo3822 = Foo3822.Foo Foo3821.foo

    let tryGetFoo (foo: Foo3822) : Foo3821 option =
        match foo with
        | Foo3822.Foo foo -> Some foo
        | Foo3822.Bar -> None
