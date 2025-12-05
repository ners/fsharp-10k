namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8620 =
    | Foo of Foo8619
    | Bar

[<RequireQualifiedAccess>]
module Foo8620 =
    let foo: Foo8620 = Foo8620.Foo Foo8619.foo

    let tryGetFoo (foo: Foo8620) : Foo8619 option =
        match foo with
        | Foo8620.Foo foo -> Some foo
        | Foo8620.Bar -> None
