namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6902 =
    | Foo of Foo6901
    | Bar

[<RequireQualifiedAccess>]
module Foo6902 =
    let foo: Foo6902 = Foo6902.Foo Foo6901.foo

    let tryGetFoo (foo: Foo6902) : Foo6901 option =
        match foo with
        | Foo6902.Foo foo -> Some foo
        | Foo6902.Bar -> None
