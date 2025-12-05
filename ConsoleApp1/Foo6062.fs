namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6062 =
    | Foo of Foo6061
    | Bar

[<RequireQualifiedAccess>]
module Foo6062 =
    let foo: Foo6062 = Foo6062.Foo Foo6061.foo

    let tryGetFoo (foo: Foo6062) : Foo6061 option =
        match foo with
        | Foo6062.Foo foo -> Some foo
        | Foo6062.Bar -> None
