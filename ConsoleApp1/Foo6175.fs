namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6175 =
    | Foo of Foo6174
    | Bar

[<RequireQualifiedAccess>]
module Foo6175 =
    let foo: Foo6175 = Foo6175.Foo Foo6174.foo

    let tryGetFoo (foo: Foo6175) : Foo6174 option =
        match foo with
        | Foo6175.Foo foo -> Some foo
        | Foo6175.Bar -> None
