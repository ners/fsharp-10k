namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6965 =
    | Foo of Foo6964
    | Bar

[<RequireQualifiedAccess>]
module Foo6965 =
    let foo: Foo6965 = Foo6965.Foo Foo6964.foo

    let tryGetFoo (foo: Foo6965) : Foo6964 option =
        match foo with
        | Foo6965.Foo foo -> Some foo
        | Foo6965.Bar -> None
