namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6933 =
    | Foo of Foo6932
    | Bar

[<RequireQualifiedAccess>]
module Foo6933 =
    let foo: Foo6933 = Foo6933.Foo Foo6932.foo

    let tryGetFoo (foo: Foo6933) : Foo6932 option =
        match foo with
        | Foo6933.Foo foo -> Some foo
        | Foo6933.Bar -> None
