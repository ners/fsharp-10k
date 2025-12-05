namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3428 =
    | Foo of Foo3427
    | Bar

[<RequireQualifiedAccess>]
module Foo3428 =
    let foo: Foo3428 = Foo3428.Foo Foo3427.foo

    let tryGetFoo (foo: Foo3428) : Foo3427 option =
        match foo with
        | Foo3428.Foo foo -> Some foo
        | Foo3428.Bar -> None
