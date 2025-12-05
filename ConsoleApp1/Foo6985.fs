namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6985 =
    | Foo of Foo6984
    | Bar

[<RequireQualifiedAccess>]
module Foo6985 =
    let foo: Foo6985 = Foo6985.Foo Foo6984.foo

    let tryGetFoo (foo: Foo6985) : Foo6984 option =
        match foo with
        | Foo6985.Foo foo -> Some foo
        | Foo6985.Bar -> None
