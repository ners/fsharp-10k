namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6917 =
    | Foo of Foo6916
    | Bar

[<RequireQualifiedAccess>]
module Foo6917 =
    let foo: Foo6917 = Foo6917.Foo Foo6916.foo

    let tryGetFoo (foo: Foo6917) : Foo6916 option =
        match foo with
        | Foo6917.Foo foo -> Some foo
        | Foo6917.Bar -> None
