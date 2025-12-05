namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8387 =
    | Foo of Foo8386
    | Bar

[<RequireQualifiedAccess>]
module Foo8387 =
    let foo: Foo8387 = Foo8387.Foo Foo8386.foo

    let tryGetFoo (foo: Foo8387) : Foo8386 option =
        match foo with
        | Foo8387.Foo foo -> Some foo
        | Foo8387.Bar -> None
