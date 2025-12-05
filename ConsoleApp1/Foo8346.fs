namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8346 =
    | Foo of Foo8345
    | Bar

[<RequireQualifiedAccess>]
module Foo8346 =
    let foo: Foo8346 = Foo8346.Foo Foo8345.foo

    let tryGetFoo (foo: Foo8346) : Foo8345 option =
        match foo with
        | Foo8346.Foo foo -> Some foo
        | Foo8346.Bar -> None
