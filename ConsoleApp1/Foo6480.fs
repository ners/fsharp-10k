namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6480 =
    | Foo of Foo6479
    | Bar

[<RequireQualifiedAccess>]
module Foo6480 =
    let foo: Foo6480 = Foo6480.Foo Foo6479.foo

    let tryGetFoo (foo: Foo6480) : Foo6479 option =
        match foo with
        | Foo6480.Foo foo -> Some foo
        | Foo6480.Bar -> None
