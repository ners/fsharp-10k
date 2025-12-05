namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8646 =
    | Foo of Foo8645
    | Bar

[<RequireQualifiedAccess>]
module Foo8646 =
    let foo: Foo8646 = Foo8646.Foo Foo8645.foo

    let tryGetFoo (foo: Foo8646) : Foo8645 option =
        match foo with
        | Foo8646.Foo foo -> Some foo
        | Foo8646.Bar -> None
