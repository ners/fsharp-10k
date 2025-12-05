namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6190 =
    | Foo of Foo6189
    | Bar

[<RequireQualifiedAccess>]
module Foo6190 =
    let foo: Foo6190 = Foo6190.Foo Foo6189.foo

    let tryGetFoo (foo: Foo6190) : Foo6189 option =
        match foo with
        | Foo6190.Foo foo -> Some foo
        | Foo6190.Bar -> None
