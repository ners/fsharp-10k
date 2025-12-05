namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6741 =
    | Foo of Foo6740
    | Bar

[<RequireQualifiedAccess>]
module Foo6741 =
    let foo: Foo6741 = Foo6741.Foo Foo6740.foo

    let tryGetFoo (foo: Foo6741) : Foo6740 option =
        match foo with
        | Foo6741.Foo foo -> Some foo
        | Foo6741.Bar -> None
