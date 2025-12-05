namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6869 =
    | Foo of Foo6868
    | Bar

[<RequireQualifiedAccess>]
module Foo6869 =
    let foo: Foo6869 = Foo6869.Foo Foo6868.foo

    let tryGetFoo (foo: Foo6869) : Foo6868 option =
        match foo with
        | Foo6869.Foo foo -> Some foo
        | Foo6869.Bar -> None
