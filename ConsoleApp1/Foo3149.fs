namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3149 =
    | Foo of Foo3148
    | Bar

[<RequireQualifiedAccess>]
module Foo3149 =
    let foo: Foo3149 = Foo3149.Foo Foo3148.foo

    let tryGetFoo (foo: Foo3149) : Foo3148 option =
        match foo with
        | Foo3149.Foo foo -> Some foo
        | Foo3149.Bar -> None
