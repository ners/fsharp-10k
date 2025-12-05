namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6174 =
    | Foo of Foo6173
    | Bar

[<RequireQualifiedAccess>]
module Foo6174 =
    let foo: Foo6174 = Foo6174.Foo Foo6173.foo

    let tryGetFoo (foo: Foo6174) : Foo6173 option =
        match foo with
        | Foo6174.Foo foo -> Some foo
        | Foo6174.Bar -> None
