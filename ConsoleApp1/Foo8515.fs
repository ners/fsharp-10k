namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8515 = Foo of Foo8514 | Bar

[<RequireQualifiedAccess>]
module Foo8515 =
    let foo: Foo8515 = Foo8515.Foo Foo8514.foo
