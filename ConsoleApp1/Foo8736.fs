namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8736 = Foo of Foo8735 | Bar

[<RequireQualifiedAccess>]
module Foo8736 =
    let foo: Foo8736 = Foo8736.Foo Foo8735.foo
