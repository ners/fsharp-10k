namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6918 =
    | Foo of Foo6917
    | Bar

[<RequireQualifiedAccess>]
module Foo6918 =
    let foo: Foo6918 = Foo6918.Foo Foo6917.foo

    let tryGetFoo (foo: Foo6918) : Foo6917 option =
        match foo with
        | Foo6918.Foo foo -> Some foo
        | Foo6918.Bar -> None
