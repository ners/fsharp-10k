namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6976 =
    | Foo of Foo6975
    | Bar

[<RequireQualifiedAccess>]
module Foo6976 =
    let foo: Foo6976 = Foo6976.Foo Foo6975.foo

    let tryGetFoo (foo: Foo6976) : Foo6975 option =
        match foo with
        | Foo6976.Foo foo -> Some foo
        | Foo6976.Bar -> None
