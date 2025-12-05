namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8366 =
    | Foo of Foo8365
    | Bar

[<RequireQualifiedAccess>]
module Foo8366 =
    let foo: Foo8366 = Foo8366.Foo Foo8365.foo

    let tryGetFoo (foo: Foo8366) : Foo8365 option =
        match foo with
        | Foo8366.Foo foo -> Some foo
        | Foo8366.Bar -> None
