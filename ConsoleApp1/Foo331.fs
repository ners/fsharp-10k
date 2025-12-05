namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo331 =
    | Foo of Foo330
    | Bar

[<RequireQualifiedAccess>]
module Foo331 =
    let foo: Foo331 = Foo331.Foo Foo330.foo

    let tryGetFoo (foo: Foo331) : Foo330 option =
        match foo with
        | Foo331.Foo foo -> Some foo
        | Foo331.Bar -> None
