namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8858 =
    | Foo of Foo8857
    | Bar

[<RequireQualifiedAccess>]
module Foo8858 =
    let foo: Foo8858 = Foo8858.Foo Foo8857.foo

    let tryGetFoo (foo: Foo8858) : Foo8857 option =
        match foo with
        | Foo8858.Foo foo -> Some foo
        | Foo8858.Bar -> None
