namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6109 =
    | Foo of Foo6108
    | Bar

[<RequireQualifiedAccess>]
module Foo6109 =
    let foo: Foo6109 = Foo6109.Foo Foo6108.foo

    let tryGetFoo (foo: Foo6109) : Foo6108 option =
        match foo with
        | Foo6109.Foo foo -> Some foo
        | Foo6109.Bar -> None
