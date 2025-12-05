namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8967 =
    | Foo of Foo8966
    | Bar

[<RequireQualifiedAccess>]
module Foo8967 =
    let foo: Foo8967 = Foo8967.Foo Foo8966.foo

    let tryGetFoo (foo: Foo8967) : Foo8966 option =
        match foo with
        | Foo8967.Foo foo -> Some foo
        | Foo8967.Bar -> None
