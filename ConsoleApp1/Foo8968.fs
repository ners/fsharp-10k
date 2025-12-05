namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8968 =
    | Foo of Foo8967
    | Bar

[<RequireQualifiedAccess>]
module Foo8968 =
    let foo: Foo8968 = Foo8968.Foo Foo8967.foo

    let tryGetFoo (foo: Foo8968) : Foo8967 option =
        match foo with
        | Foo8968.Foo foo -> Some foo
        | Foo8968.Bar -> None
