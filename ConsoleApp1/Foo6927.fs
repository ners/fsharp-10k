namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6927 =
    | Foo of Foo6926
    | Bar

[<RequireQualifiedAccess>]
module Foo6927 =
    let foo: Foo6927 = Foo6927.Foo Foo6926.foo

    let tryGetFoo (foo: Foo6927) : Foo6926 option =
        match foo with
        | Foo6927.Foo foo -> Some foo
        | Foo6927.Bar -> None
