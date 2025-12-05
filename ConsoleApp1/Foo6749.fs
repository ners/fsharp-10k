namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6749 =
    | Foo of Foo6748
    | Bar

[<RequireQualifiedAccess>]
module Foo6749 =
    let foo: Foo6749 = Foo6749.Foo Foo6748.foo

    let tryGetFoo (foo: Foo6749) : Foo6748 option =
        match foo with
        | Foo6749.Foo foo -> Some foo
        | Foo6749.Bar -> None
