namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6842 =
    | Foo of Foo6841
    | Bar

[<RequireQualifiedAccess>]
module Foo6842 =
    let foo: Foo6842 = Foo6842.Foo Foo6841.foo

    let tryGetFoo (foo: Foo6842) : Foo6841 option =
        match foo with
        | Foo6842.Foo foo -> Some foo
        | Foo6842.Bar -> None
