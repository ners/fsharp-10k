namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8347 =
    | Foo of Foo8346
    | Bar

[<RequireQualifiedAccess>]
module Foo8347 =
    let foo: Foo8347 = Foo8347.Foo Foo8346.foo

    let tryGetFoo (foo: Foo8347) : Foo8346 option =
        match foo with
        | Foo8347.Foo foo -> Some foo
        | Foo8347.Bar -> None
