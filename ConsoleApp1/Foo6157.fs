namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6157 =
    | Foo of Foo6156
    | Bar

[<RequireQualifiedAccess>]
module Foo6157 =
    let foo: Foo6157 = Foo6157.Foo Foo6156.foo

    let tryGetFoo (foo: Foo6157) : Foo6156 option =
        match foo with
        | Foo6157.Foo foo -> Some foo
        | Foo6157.Bar -> None
