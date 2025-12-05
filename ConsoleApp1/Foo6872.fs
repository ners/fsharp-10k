namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6872 =
    | Foo of Foo6871
    | Bar

[<RequireQualifiedAccess>]
module Foo6872 =
    let foo: Foo6872 = Foo6872.Foo Foo6871.foo

    let tryGetFoo (foo: Foo6872) : Foo6871 option =
        match foo with
        | Foo6872.Foo foo -> Some foo
        | Foo6872.Bar -> None
