namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9200 =
    | Foo of Foo9199
    | Bar

[<RequireQualifiedAccess>]
module Foo9200 =
    let foo: Foo9200 = Foo9200.Foo Foo9199.foo

    let tryGetFoo (foo: Foo9200) : Foo9199 option =
        match foo with
        | Foo9200.Foo foo -> Some foo
        | Foo9200.Bar -> None
