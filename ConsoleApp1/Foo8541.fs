namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8541 = Foo of Foo8540 | Bar

[<RequireQualifiedAccess>]
module Foo8541 =
    let foo: Foo8541 = Foo8541.Foo Foo8540.foo
