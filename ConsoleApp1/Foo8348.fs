namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8348 = Foo of Foo8347 | Bar

[<RequireQualifiedAccess>]
module Foo8348 =
    let foo: Foo8348 = Foo8348.Foo Foo8347.foo
