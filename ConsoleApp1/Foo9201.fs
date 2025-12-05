namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9201 =
    | Foo of Foo9200
    | Bar

[<RequireQualifiedAccess>]
module Foo9201 =
    let foo: Foo9201 = Foo9201.Foo Foo9200.foo

    let tryGetFoo (foo: Foo9201) : Foo9200 option =
        match foo with
        | Foo9201.Foo foo -> Some foo
        | Foo9201.Bar -> None
