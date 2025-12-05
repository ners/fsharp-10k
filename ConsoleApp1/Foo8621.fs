namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8621 =
    | Foo of Foo8620
    | Bar

[<RequireQualifiedAccess>]
module Foo8621 =
    let foo: Foo8621 = Foo8621.Foo Foo8620.foo

    let tryGetFoo (foo: Foo8621) : Foo8620 option =
        match foo with
        | Foo8621.Foo foo -> Some foo
        | Foo8621.Bar -> None
