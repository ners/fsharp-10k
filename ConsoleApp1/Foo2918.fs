namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2918 =
    | Foo of Foo2917
    | Bar

[<RequireQualifiedAccess>]
module Foo2918 =
    let foo: Foo2918 = Foo2918.Foo Foo2917.foo

    let tryGetFoo (foo: Foo2918) : Foo2917 option =
        match foo with
        | Foo2918.Foo foo -> Some foo
        | Foo2918.Bar -> None
