namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6245 =
    | Foo of Foo6244
    | Bar

[<RequireQualifiedAccess>]
module Foo6245 =
    let foo: Foo6245 = Foo6245.Foo Foo6244.foo

    let tryGetFoo (foo: Foo6245) : Foo6244 option =
        match foo with
        | Foo6245.Foo foo -> Some foo
        | Foo6245.Bar -> None
