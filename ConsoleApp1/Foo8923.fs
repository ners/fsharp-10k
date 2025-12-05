namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8923 =
    | Foo of Foo8922
    | Bar

[<RequireQualifiedAccess>]
module Foo8923 =
    let foo: Foo8923 = Foo8923.Foo Foo8922.foo

    let tryGetFoo (foo: Foo8923) : Foo8922 option =
        match foo with
        | Foo8923.Foo foo -> Some foo
        | Foo8923.Bar -> None
