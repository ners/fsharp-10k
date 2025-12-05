namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6372 =
    | Foo of Foo6371
    | Bar

[<RequireQualifiedAccess>]
module Foo6372 =
    let foo: Foo6372 = Foo6372.Foo Foo6371.foo

    let tryGetFoo (foo: Foo6372) : Foo6371 option =
        match foo with
        | Foo6372.Foo foo -> Some foo
        | Foo6372.Bar -> None
