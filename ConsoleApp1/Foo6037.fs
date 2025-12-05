namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6037 =
    | Foo of Foo6036
    | Bar

[<RequireQualifiedAccess>]
module Foo6037 =
    let foo: Foo6037 = Foo6037.Foo Foo6036.foo

    let tryGetFoo (foo: Foo6037) : Foo6036 option =
        match foo with
        | Foo6037.Foo foo -> Some foo
        | Foo6037.Bar -> None
