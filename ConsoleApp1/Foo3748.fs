namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3748 =
    | Foo of Foo3747
    | Bar

[<RequireQualifiedAccess>]
module Foo3748 =
    let foo: Foo3748 = Foo3748.Foo Foo3747.foo

    let tryGetFoo (foo: Foo3748) : Foo3747 option =
        match foo with
        | Foo3748.Foo foo -> Some foo
        | Foo3748.Bar -> None
