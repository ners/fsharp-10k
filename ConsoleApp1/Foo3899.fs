namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3899 =
    | Foo of Foo3898
    | Bar

[<RequireQualifiedAccess>]
module Foo3899 =
    let foo: Foo3899 = Foo3899.Foo Foo3898.foo

    let tryGetFoo (foo: Foo3899) : Foo3898 option =
        match foo with
        | Foo3899.Foo foo -> Some foo
        | Foo3899.Bar -> None
