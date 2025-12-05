namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9915 =
    | Foo of Foo9914
    | Bar

[<RequireQualifiedAccess>]
module Foo9915 =
    let foo: Foo9915 = Foo9915.Foo Foo9914.foo

    let tryGetFoo (foo: Foo9915) : Foo9914 option =
        match foo with
        | Foo9915.Foo foo -> Some foo
        | Foo9915.Bar -> None
