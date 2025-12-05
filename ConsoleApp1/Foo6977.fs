namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6977 =
    | Foo of Foo6976
    | Bar

[<RequireQualifiedAccess>]
module Foo6977 =
    let foo: Foo6977 = Foo6977.Foo Foo6976.foo

    let tryGetFoo (foo: Foo6977) : Foo6976 option =
        match foo with
        | Foo6977.Foo foo -> Some foo
        | Foo6977.Bar -> None
