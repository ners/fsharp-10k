namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6076 =
    | Foo of Foo6075
    | Bar

[<RequireQualifiedAccess>]
module Foo6076 =
    let foo: Foo6076 = Foo6076.Foo Foo6075.foo

    let tryGetFoo (foo: Foo6076) : Foo6075 option =
        match foo with
        | Foo6076.Foo foo -> Some foo
        | Foo6076.Bar -> None
