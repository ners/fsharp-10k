namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6059 =
    | Foo of Foo6058
    | Bar

[<RequireQualifiedAccess>]
module Foo6059 =
    let foo: Foo6059 = Foo6059.Foo Foo6058.foo

    let tryGetFoo (foo: Foo6059) : Foo6058 option =
        match foo with
        | Foo6059.Foo foo -> Some foo
        | Foo6059.Bar -> None
