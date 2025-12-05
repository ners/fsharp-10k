namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6027 =
    | Foo of Foo6026
    | Bar

[<RequireQualifiedAccess>]
module Foo6027 =
    let foo: Foo6027 = Foo6027.Foo Foo6026.foo

    let tryGetFoo (foo: Foo6027) : Foo6026 option =
        match foo with
        | Foo6027.Foo foo -> Some foo
        | Foo6027.Bar -> None
