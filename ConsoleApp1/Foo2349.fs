namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2349 = Foo of Foo2348 | Bar

[<RequireQualifiedAccess>]
module Foo2349 =
    let foo: Foo2349 = Foo2349.Foo Foo2348.foo
