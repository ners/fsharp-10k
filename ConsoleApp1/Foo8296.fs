namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8296 = Foo of Foo8295 | Bar

[<RequireQualifiedAccess>]
module Foo8296 =
    let foo: Foo8296 = Foo8296.Foo Foo8295.foo
