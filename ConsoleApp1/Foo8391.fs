namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8391 =
    | Foo of Foo8390
    | Bar

[<RequireQualifiedAccess>]
module Foo8391 =
    let foo: Foo8391 = Foo8391.Foo Foo8390.foo

    let tryGetFoo (foo: Foo8391) : Foo8390 option =
        match foo with
        | Foo8391.Foo foo -> Some foo
        | Foo8391.Bar -> None
