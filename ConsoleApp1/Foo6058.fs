namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6058 =
    | Foo of Foo6057
    | Bar

[<RequireQualifiedAccess>]
module Foo6058 =
    let foo: Foo6058 = Foo6058.Foo Foo6057.foo

    let tryGetFoo (foo: Foo6058) : Foo6057 option =
        match foo with
        | Foo6058.Foo foo -> Some foo
        | Foo6058.Bar -> None
