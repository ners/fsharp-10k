namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8349 = Foo of Foo8348 | Bar

[<RequireQualifiedAccess>]
module Foo8349 =
    let foo: Foo8349 = Foo8349.Foo Foo8348.foo
