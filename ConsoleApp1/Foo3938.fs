namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3938 =
    | Foo of Foo3937
    | Bar

[<RequireQualifiedAccess>]
module Foo3938 =
    let foo: Foo3938 = Foo3938.Foo Foo3937.foo

    let tryGetFoo (foo: Foo3938) : Foo3937 option =
        match foo with
        | Foo3938.Foo foo -> Some foo
        | Foo3938.Bar -> None
