namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5869 =
    | Foo of Foo5868
    | Bar

[<RequireQualifiedAccess>]
module Foo5869 =
    let foo: Foo5869 = Foo5869.Foo Foo5868.foo

    let tryGetFoo (foo: Foo5869) : Foo5868 option =
        match foo with
        | Foo5869.Foo foo -> Some foo
        | Foo5869.Bar -> None
